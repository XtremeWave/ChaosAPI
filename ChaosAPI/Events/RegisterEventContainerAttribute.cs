using System;

namespace ChaosAPI.Events;

/// <summary>
/// Register a container of <see cref="ChaosEvent"/>s.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class RegisterEventContainerAttribute : Attribute;
