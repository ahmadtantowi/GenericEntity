using System;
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

            source.ApplyEntityRegistration(callerEntity, Assembly.GetCallingAssembly());
        }

        internal static void ApplyEntityRegistration(this ModelBuilder source, Type entityMarker, Assembly configurationAssembly)
        {
            source.ApplyConfigurationsFromAssembly(configurationAssembly, x
                => !(x.BaseType is null)
                && x.BaseType.GenericTypeArguments.Length != 0
                && entityMarker.IsAssignableFrom(x.BaseType.GenericTypeArguments[0]));

            var assemblies = entityMarker.Assembly.GetTypes();
            var entities = assemblies.Where(d => entityMarker.IsAssignableFrom(d) && !d.IsInterface);

            foreach (var entity in entities)
            {
                var configuration = assemblies
                    .Where(d => typeof(IEntityTypeConfiguration<>).MakeGenericType(entity).IsAssignableFrom(d) && !d.IsInterface)
                    .OrderByDescending(d => d.Name)
                    .FirstOrDefault();
                if (configuration == null)
                    source.Entity(entity);
            }
        }
    }
}