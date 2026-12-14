
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TrainingPlan.Data;
using TrainingPlan.Services;
using TrainingPlan.Tests.Infrastructure;

namespace TrainingPlan.Tests
{
    public class MembershipLookupServiceIntegrationTests
    {
        [Fact]
        public void MembershipLookupService_ShouldBeScoped()
        {
            using var factory = new TestWebApplicationFactory();

            using var scope1 = factory.Services.CreateScope();
            using var scope2 = factory.Services.CreateScope();

            var service1 = scope1.ServiceProvider
                .GetRequiredService<MembershipLookupService>();

            var service2 = scope1.ServiceProvider
                .GetRequiredService<MembershipLookupService>();

            var service3 = scope2.ServiceProvider
                .GetRequiredService<MembershipLookupService>();

            Assert.Same(service1, service2);
            Assert.NotSame(service1, service3);
        }

        [Fact]
        public void MembershipLookupService_WhenRegisteredAsSingleton_ShouldRejectScopedDbContext()
        {
            var services = new ServiceCollection();

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite("Data Source=:memory:"));

            // Deliberately reproduce the Day 1 captive dependency.
            services.AddSingleton<MembershipLookupService>();

            var exception = Assert.Throws<AggregateException>(() =>
            {
                using var provider = services.BuildServiceProvider(
                    new ServiceProviderOptions
                    {
                        ValidateScopes = true,
                        ValidateOnBuild = true
                    });
            });

            var validationException = Assert.Single(
                exception.Flatten().InnerExceptions);

            Assert.IsType<InvalidOperationException>(
                validationException);

            Assert.Contains(
                $"Cannot consume scoped service '{typeof(AppDbContext)}'",
                validationException.Message);

            Assert.Contains(
                $"from singleton '{typeof(MembershipLookupService)}'",
                validationException.Message);
        }
    }
}
