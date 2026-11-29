using System;

namespace ChaosAPI.PluginLoading;

/// <summary>
/// Skip an element during plugin loading.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, Inherited = false)]
public class ChaosIgnoreAttribute : Attribute;
