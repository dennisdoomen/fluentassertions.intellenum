using System.Linq;
using FluentAssertions.Equivalency;
using FluentAssertions.Equivalency.Steps;
using Xunit;

namespace FluentAssertions.Intellenum.Specs;

public class EquivalencyPlanExtensionsSpecs
{
    [Fact]
    public void Intellenums_are_handled_right_before_regular_enums()
    {
        // Arrange
        var plan = new EquivalencyPlan();

        // Act
        plan.AddIntellenum();

        // Assert
        plan.Select(step => step.GetType()).Should()
            .ContainInConsecutiveOrder(typeof(IntellenumEquivalencyStep), typeof(EnumEqualityStep));
    }

    [Fact]
    public void Adding_the_support_twice_has_no_effect()
    {
        // Arrange
        var plan = new EquivalencyPlan();
        plan.AddIntellenum();

        // Act
        plan.AddIntellenum();

        // Assert
        plan.OfType<IntellenumEquivalencyStep>().Should().ContainSingle();
    }

    [Fact]
    public void The_support_is_registered_automatically()
    {
        // Act / Assert
        AssertionConfiguration.Current.Equivalency.Plan.OfType<IntellenumEquivalencyStep>().Should().ContainSingle();
    }
}
