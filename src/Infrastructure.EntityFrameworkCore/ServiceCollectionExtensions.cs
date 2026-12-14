#if NET || NETSTANDARD
using SharedKernel.Application.Transactions;
using SharedKernel.Infrastructure.EntityFrameworkCore.Transactions;
#endif
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Application.Security;
using SharedKernel.Application.System;
using SharedKernel.Application.Validator;
using SharedKernel.Infrastructure.Data.DbContexts;
using SharedKernel.Infrastructure.Data.Services;
using SharedKernel.Infrastructure.EntityFrameworkCore.Data.Queries;
using SharedKernel.Infrastructure.EntityFrameworkCore.Data.Services;
using SharedKernel.Infrastructure.System;
using SharedKernel.Infrastructure.Validator;

namespace SharedKernel.Infrastructure.EntityFrameworkCore;

/// <summary> . </summary>
public static class ServiceCollectionExtensions
{
    /// <summary> Register common Ef Core data services. </summary>
    public static IServiceCollection AddSharedKernelEntityFramework<TDbContext>(this IServiceCollection services,
        ServiceLifetime serviceLifetime) where TDbContext : EntityFrameworkDbContext
    {
#if NETFRAMEWORK || NETSTANDARD2_0
        services.AddTransient(typeof(IDbContextFactory<>), typeof(DbContextFactory<>));
#else
        services.AddDbContextFactory<TDbContext>(lifetime: ServiceLifetime.Scoped);
#endif

        services.Add(new ServiceDescriptor(typeof(IDbContextAsync), sp => sp.GetRequiredService<TDbContext>(),
            serviceLifetime));

        return services
            .AddTransient<IAuditableService, AuditableService>()
            .AddTransient<IClassValidatorService, ClassValidatorService>()
            .AddTransient<IDateTime, MachineDateTime>()
            .AddTransient<IEntityAuditableService, EntityAuditableService>()
            .AddTransient<IGuid, GuidGenerator>()
            .AddTransient<IIdentityService, DefaultIdentityService>()
#if NET || NETSTANDARD
            .AddTransient<ITransactionManager>(sp =>
                new EntityFrameworkTransactionManager(sp.GetRequiredService<TDbContext>()))
#endif
            .AddTransient(typeof(EntityFrameworkCoreQueryProvider<>));
    }
}
