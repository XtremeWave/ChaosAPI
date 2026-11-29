using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using ChaosAPI.PluginLoading;
using ChaosAPI.Utilities;

namespace ChaosAPI.Events;

/// <summary>
/// Chaos Event manager.
/// </summary>
public static class ChaosEventManager
{
    private static readonly Dictionary<Type, List<ChaosEventHandle>> EventHandlers = [];
    private static readonly Dictionary<Type, List<ChaosEventHandle>> EventHandlersToLoad = [];
    private static readonly Comparer<ChaosEventHandle> EventComparer = Comparer<ChaosEventHandle>.Create((a, b) => a.Priority.CompareTo(b.Priority));

    /// <summary>
    /// Gets the list of all registered <see cref="ChaosEvent"/> types.
    /// Generic event types are registered as their generic type definitions.
    /// </summary>
    public static IReadOnlyList<Type> EventTypes { get; internal set; } = [];

    internal static List<Type> InternalEventTypes { get; } = [];

    private static readonly Dictionary<Type, HashSet<Type>> TrackedEventTypes = [];

    private static bool loadFinalized = false;

    /// <summary>
    /// Invoke a <see cref="ChaosEvent"/>.
    /// </summary>
    /// <param name="eventInstance">The <typeparamref name="T"/> instance.</param>
    /// <typeparam name="T">Type of Event.</typeparam>
    /// <returns>If there was an event handler invoked for this event, return <see langword="true"/>. Otherwise, return <see langword="false"/>.</returns>
    public static bool InvokeEvent<T>(this T eventInstance)
        where T : ChaosEvent
    {
        return eventInstance.InvokeEvent(typeof(T));
    }

    /// <summary>
    /// Invoke a <see cref="ChaosEvent"/> and use a specific type to find the handlers.
    /// </summary>
    /// <param name="eventInstance">The <see cref="ChaosEvent"/> instance.</param>
    /// <param name="type">The type to use for handler lookup.</param>
    /// <returns>If there was an event handler invoked for this event, return <see langword="true"/>. Otherwise, return <see langword="false"/>.</returns>
    public static bool InvokeEvent(this ChaosEvent eventInstance, Type type)
    {
        var trackedType = type.GetTrackedType();
        var callableHandlers = new List<ChaosEventHandle>();

        if (EventHandlers.TryGetValue(trackedType, out var handlers))
        {
            callableHandlers.AddRange(handlers.Where(x => x.IsTriggeredBy(type)));
        }

        if (!loadFinalized && EventHandlersToLoad.TryGetValue(trackedType, out var pendingHandlers))
        {
            callableHandlers.AddRange(pendingHandlers.Where(x => x.IsTriggeredBy(type)));
        }

        if (callableHandlers.Count == 0)
        {
            return false;
        }

        callableHandlers.Sort(EventComparer);

        foreach (var handler in callableHandlers)
        {
            try
            {
                handler.EventHandler.DynamicInvoke(eventInstance);
            }
            catch (Exception ex)
            {
                Error($"Error invoking event handler for {type.Name}: {ex}");
            }
        }

        return true;
    }

    internal static bool RegisterEventType(Type type, in ChaosPluginManager.RegistrationContext context)
    {
        if (type.IsAbstract || !type.IsSubclassOf(typeof(ChaosEvent)))
        {
            return false;
        }

        AddTypeToTracked(type);

        // subtypes are added to their supertypes, regardless of which were added first
        TrackedEventTypes[type].UnionWith(InternalEventTypes.Where(x => x.IsSubclassOfWithGeneric(type)));
        foreach (var supertype in InternalEventTypes.Where(x => type.IsSubclassOfWithGeneric(x)))
        {
            AddTypeToTracked(supertype, type);
        }

        context.PluginInfo.InternalEventTypes.Add(type);
        InternalEventTypes.Add(type);

        return true;
    }

    private static void AddTypeToTracked(Type eventType, Type trackedAs = null!)
    {
        if (eventType.IsAbstract)
        {
            return;
        }

        if (!TrackedEventTypes.TryGetValue(eventType, out var trackedEvents))
        {
            trackedEvents = [];
            TrackedEventTypes.Add(eventType, trackedEvents);
        }

        trackedAs ??= eventType;
        trackedEvents.Add(trackedAs);
    }

    /// <summary>
    /// Register a <see cref="ChaosEvent"/> handler.
    /// </summary>
    /// <param name="type">The type of <see cref="ChaosEvent"/> event.</param>
    /// <param name="methodInfo">The <see cref="MethodInfo"/> of the event handler.</param>
    /// <param name="priority">The priority of the event handler. Lower values are called first.</param>
    /// <param name="invokeOnSubtype">Whether the event handler should also be triggered by subclasses of the <see cref="ChaosEvent"/> type of the handler.</param>
    /// <returns>A <see cref="ChaosEventHandle"/> to use when unregistering the event.</returns>
    public static ChaosEventHandle RegisterEventHandler(Type type, MethodInfo methodInfo, int priority, bool invokeOnSubtype)
    {
        if (!type.IsAssignableTo(typeof(ChaosEvent)))
        {
            throw new InvalidOperationException($"Type must be a subclass of ChaosEvent: {type.FullName}");
        }

        var @delegate = Delegate.CreateDelegate(typeof(Action<>).MakeGenericType(type), methodInfo);
        return RegisterEventHandler(type, @delegate, priority, invokeOnSubtype);
    }

    /// <inheritdoc cref="RegisterEventHandler(Type, MethodInfo, int, bool)"/>
    public static ChaosEventHandle RegisterEventHandler(Type type, MethodInfo methodInfo, int priority)
    {
        return RegisterEventHandler(type, methodInfo, priority, false);
    }

    /// <inheritdoc cref="RegisterEventHandler(Type, MethodInfo, int, bool)"/>
    public static ChaosEventHandle RegisterEventHandler(Type type, MethodInfo methodInfo, bool invokeOnSubtype)
    {
        return RegisterEventHandler(type, methodInfo, 0, invokeOnSubtype);
    }

    /// <inheritdoc cref="RegisterEventHandler(Type, MethodInfo, int, bool)"/>
    public static ChaosEventHandle RegisterEventHandler(Type type, MethodInfo methodInfo)
    {
        return RegisterEventHandler(type, methodInfo, 0, false);
    }

    /// <summary>
    /// Register a <see cref="ChaosEvent"/> handler.
    /// </summary>
    /// <param name="methodInfo">The <see cref="MethodInfo"/> of the event handler.</param>
    /// <param name="priority">The priority of the event handler. Lower values are called first.</param>
    /// <param name="invokeOnSubtype">Whether the event handler should also be triggered by subclasses of the <see cref="ChaosEvent"/> type of the handler.</param>
    /// <returns>A <see cref="ChaosEventHandle"/> to use when unregistering the event.</returns>
    public static ChaosEventHandle RegisterEventHandler(MethodInfo methodInfo, int priority, bool invokeOnSubtype)
    {
        return RegisterEventHandler(methodInfo.GetParameters()[0].ParameterType, methodInfo, priority, invokeOnSubtype);
    }

    /// <inheritdoc cref="RegisterEventHandler(MethodInfo, int, bool)"/>
    public static ChaosEventHandle RegisterEventHandler(MethodInfo methodInfo, int priority)
    {
        return RegisterEventHandler(methodInfo, priority, false);
    }

    /// <inheritdoc cref="RegisterEventHandler(MethodInfo, int, bool)"/>
    public static ChaosEventHandle RegisterEventHandler(MethodInfo methodInfo, bool invokeOnSubtype)
    {
        return RegisterEventHandler(methodInfo, 0, invokeOnSubtype);
    }

    /// <inheritdoc cref="RegisterEventHandler(MethodInfo, int, bool)"/>
    public static ChaosEventHandle RegisterEventHandler(MethodInfo methodInfo)
    {
        return RegisterEventHandler(methodInfo, 0, false);
    }

    /// <summary>
    /// Register a <typeparamref name="T"/> handler.
    /// </summary>
    /// <param name="handler">The callback method/handler for the event.</param>
    /// <param name="priority">The priority of the event handler. Lower values are called first.</param>
    /// <param name="invokeOnSubtype">Whether the event handler should also be triggered by subclasses of the <see cref="ChaosEvent"/> type of the handler.</param>
    /// <typeparam name="T">Type of <see cref="ChaosEvent"/> event.</typeparam>
    /// <returns>A <see cref="ChaosEventHandle"/> to use when unregistering the event.</returns>
    public static ChaosEventHandle RegisterEventHandler<T>(Action<T> handler, int priority, bool invokeOnSubtype)
        where T : ChaosEvent
    {
        return RegisterEventHandler(typeof(T), handler, priority, invokeOnSubtype);
    }

    /// <inheritdoc cref="RegisterEventHandler{T}(Action{T}, int, bool)"/>
    public static ChaosEventHandle RegisterEventHandler<T>(Action<T> handler, int priority)
        where T : ChaosEvent
    {
        return RegisterEventHandler(handler, priority, false);
    }

    /// <inheritdoc cref="RegisterEventHandler{T}(Action{T}, int, bool)"/>
    public static ChaosEventHandle RegisterEventHandler<T>(Action<T> handler, bool invokeOnSubtype)
        where T : ChaosEvent
    {
        return RegisterEventHandler(handler, 0, invokeOnSubtype);
    }

    /// <inheritdoc cref="RegisterEventHandler{T}(Action{T}, int, bool)"/>
    public static ChaosEventHandle RegisterEventHandler<T>(Action<T> handler)
        where T : ChaosEvent
    {
        return RegisterEventHandler(handler, 0, false);
    }

    /// <summary>
    /// Register a <see cref="ChaosEvent"/> handler.
    /// </summary>
    /// <param name="type">The type of <see cref="ChaosEvent"/> event.</param>
    /// <param name="delegate">The <see cref="Delegate"/> method/handler for the event.</param>
    /// <param name="priority">The priority of the event handler. Lower values are called first.</param>
    /// <param name="invokeOnSubtype">Whether the event handler should also be triggered by subclasses of the <see cref="ChaosEvent"/> type of the handler.</param>
    /// <returns>A <see cref="ChaosEventHandle"/> to use when unregistering the event.</returns>
    private static ChaosEventHandle RegisterEventHandler(Type type, Delegate @delegate, int priority, bool invokeOnSubtype)
    {
        var eventHandler = new ChaosEventHandle(@delegate, priority, type, invokeOnSubtype);
        EventHandlerAdded(type, eventHandler);
        return eventHandler;
    }

    private static Type GetTrackedType(this Type type)
    {
        if (type.IsGenericType)
        {
            return type.GetGenericTypeDefinition();
        }

        return type;
    }

    private static void EventHandlerAdded(Type type, ChaosEventHandle eventHandler)
    {
        if (!loadFinalized)
        {
            EventHandlersToLoad.TryAdd(type, []);
            EventHandlersToLoad[type].Add(eventHandler);
            return;
        }

        if (!TrackedEventTypes.TryGetValue(type.GetTrackedType(), out var trackedEvents))
        {
            return;
        }

        foreach (Type eventType in trackedEvents)
        {
            var handlers = EventHandlers[eventType];
            var index = handlers.BinarySearch(eventHandler, EventComparer);

            if (index < 0)
            {
                index = ~index;
            }

            handlers.Insert(index, eventHandler);
        }
    }

    /// <summary>
    /// Unregister a <see cref="ChaosEvent"/> handler using the <see cref="ChaosEventHandle"/>.
    /// </summary>
    /// <param name="eventHandle">A handle to the event.</param>
    /// <returns><see langword="true"/> if the event was unregistered successfully, <see langword="false"/> otherwise.</returns>
    public static bool UnregisterEventHandler(ChaosEventHandle eventHandle)
    {
        if (!loadFinalized)
        {
            if (!EventHandlersToLoad.TryGetValue(eventHandle.EventType, out var handlersToLoad))
            {
                return false;
            }

            if (!handlersToLoad.Remove(eventHandle))
            {
                return false;
            }

            return true;
        }

        if (!TrackedEventTypes.TryGetValue(eventHandle.EventType.GetTrackedType(), out var eventTypes))
        {
            return false;
        }

        var removed = false;
        foreach (var type in eventTypes)
        {
            if (EventHandlers.TryGetValue(type, out var handlers))
            {
                removed |= handlers.Remove(eventHandle);
            }
        }

        return removed;
    }

    internal static void OnLoadFinalize()
    {
        loadFinalized = true;
        EventTypes = new ReadOnlyCollection<Type>(InternalEventTypes);

        foreach (var eventType in EventTypes)
        {
            EventHandlers.Add(eventType, []);
        }

        foreach (var (concreteType, eventHandlers) in EventHandlersToLoad)
        {
            foreach (var eventHandler in eventHandlers)
            {
                EventHandlerAdded(concreteType, eventHandler);
            }

            eventHandlers.Clear();
        }

        EventHandlersToLoad.Clear();
    }

    internal static bool RegisterEvents(Type type, in ChaosPluginManager.RegistrationContext context)
    {
        var hasContainerAttribute = type.IsDefined<RegisterEventContainerAttribute>();

        if (!context.ChaosPlugin.ForceRegisterEvents && !hasContainerAttribute)
        {
            return false;
        }

        foreach (var method in type.GetMethods(ChaosPluginManager.DeclaredStaticMembers))
        {
            if (!method.TryGetCustomAttribute<RegisterEventAttribute>(out var eventAttribute))
                continue;

            var parameters = method.GetParameters();

            if (parameters.Length != 1 || !parameters[0].ParameterType.IsSubclassOf(typeof(ChaosEvent)))
            {
                Error($"Invalid event registration method {method.Name} in {type.Name}");
                continue;
            }

            RegisterEventHandler(parameters[0].ParameterType, method, eventAttribute.Priority, eventAttribute.InvokeOnSubtype);
        }

        return hasContainerAttribute;
    }
}
