using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using GenericEntity.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace GenericEntity.Extensions
{
    public static class ModelBuilderExtension
    {
        public static void ApplyEntityRegistration(this ModelBuilder source)
        {
            var callerMethod = new StackTrace().GetFrame(1).GetMethod();
            var callerType = callerMethod.ReflectedType;

            var callerEntity = callerType.GetInterfaces()
                .First(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IAppDbContext<>))
                .GenericTypeArguments[0];

            source.ApplyEntityRegistration(
                callerEntity,
                new[] { callerEntity.Assembly },
                new[] { Assembly.GetCallingAssembly() });
        }

        public static void ApplyEntityRegistration<TEntity>(this ModelBuilder source, params Assembly[] assemblies)
            where TEntity : class, IEntity
        {
            if (assemblies is null || assemblies.Length == 0)
                assemblies = new[] { typeof(TEntity).Assembly, Assembly.GetCallingAssembly() };

            source.ApplyEntityRegistration(typeof(TEntity), assemblies, assemblies);
        }

        private static void ApplyEntityRegistration(
            this ModelBuilder source,
            Type entityMarker,
            IEnumerable<Assembly> entityAssemblies,
            IEnumerable<Assembly> configurationAssemblies)
        {
            var entityTypes = entityAssemblies
                .Distinct()
                .SelectMany(x => x.GetTypes())
                .Where(x => entityMarker.IsAssignableFrom(x) && x.IsClass && !x.IsAbstract && !x.ContainsGenericParameters)
                .ToArray();
            var configurationAssemblyList = configurationAssemblies.Distinct().ToArray();
            var configuredEntityTypes = configurationAssemblyList
                .SelectMany(x => x.GetTypes())
                .SelectMany(GetConfiguredEntityTypes)
                .Where(entityMarker.IsAssignableFrom)
                .ToArray();

            foreach (var assembly in configurationAssemblyList)
            {
                source.ApplyConfigurationsFromAssembly(assembly, x
                    => GetConfiguredEntityTypes(x).Any(entityMarker.IsAssignableFrom));
            }

            foreach (var entityType in entityTypes)
            {
                if (!configuredEntityTypes.Contains(entityType))
                    source.Entity(entityType);
            }
        }

        private static IEnumerable<Type> GetConfiguredEntityTypes(Type configurationType)
        {
            if (!configurationType.IsClass || configurationType.IsAbstract || configurationType.ContainsGenericParameters)
                return Enumerable.Empty<Type>();

            return configurationType.GetInterfaces()
                .Where(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IEntityTypeConfiguration<>))
                .Select(x => x.GenericTypeArguments[0]);
        }
    }
}