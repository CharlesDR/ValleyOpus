using ValleyOpus.Engine.Codex;
using ValleyOpus.Engine.Model;
using ValleyOpus.Engine.Registry;

namespace ValleyOpus.Engine.Products;

/// <summary>Why a staged pair on the Infuse tab won't stay or can't be struck yet (doc 16 §3a).</summary>
public enum InfuseProblem
{
    None,

    /// <summary>The Element has no vial form: "No effect".</summary>
    NoVialForm,

    /// <summary>The Element makes a different form: the line names the right container.</summary>
    WrongContainer,

    /// <summary>Too few Elements for the stack of containers: "Needs 2 more Motus"; it waits.</summary>
    Short,

    /// <summary>The farm hasn't held or revealed the Element yet, so its vial isn't known.</summary>
    NotKnown,

    /// <summary>The item isn't an Element or isn't an empty container.</summary>
    NotInfusable,
}

/// <param name="Vial">The vial row, when the Element has one.</param>
/// <param name="Count">Vials the pair makes now.</param>
/// <param name="ElementsUsed">Elements the pair uses.</param>
/// <param name="ContainersUsed">Containers the pair uses.</param>
/// <param name="Problem">Why it can't stay or can't be struck.</param>
/// <param name="Short">Elements missing, for <see cref="InfuseProblem.Short"/>.</param>
/// <param name="RightContainer">The container the Element wants, for <see cref="InfuseProblem.WrongContainer"/>.</param>
public sealed record InfusePlan(VialRow? Vial, int Count, int ElementsUsed, int ContainersUsed, InfuseProblem Problem, int Short = 0, string? RightContainer = null)
{
    /// <summary>The pair stays on the worktop under a bell (it may still wait for more Elements).</summary>
    public bool Stays => this.Problem is InfuseProblem.None or InfuseProblem.Short;

    /// <summary>Infuse strikes it.</summary>
    public bool Ready => this.Problem == InfuseProblem.None && this.Count > 0;
}

/// <summary>
/// The Infuse tab's rules (doc 15 §2a, doc 16 §3a): one Element and one empty container make one vial; the Element
/// decides the form, each form has its container, and the preview shows exactly what Infuse will use and make.
/// There is no failure and no residue.
/// </summary>
public sealed class Infusion
{
    private readonly ContentRegistry registry;

    public Infusion(ContentRegistry registry) => this.registry = registry;

    /// <summary>The vial an Element makes, by the Element's item ID.</summary>
    public VialRow? VialFor(string elementItemId)
    {
        string? id = this.registry.SubstanceForItem(elementItemId)?.Id ?? this.registry.PrimeForItem(elementItemId)?.Id;
        return id != null && this.registry.Vials.TryGet(id, out VialRow vial) ? vial : null;
    }

    /// <summary>Whether an item is an empty container some vial uses.</summary>
    public bool IsContainer(string qualifiedItemId)
        => this.registry.Vials.All.Any(v => Ids.QualifyItem(v.Container).Equals(qualifiedItemId, StringComparison.OrdinalIgnoreCase));

    /// <summary>Whether the farm knows this Element's vial: its <c>item:</c> key is set (doc 07).</summary>
    public static bool Known(string elementItemId, Func<string, bool> hasKey) => hasKey(CodexKeys.Item(Ids.QualifyItem(elementItemId)));

    /// <summary>Plans one stack of containers with one Element.</summary>
    /// <param name="elementItemId">The Element brought to the stack.</param>
    /// <param name="elementsHave">How many of that Element (at that quality) the player can use.</param>
    /// <param name="containerItemId">The stack's container.</param>
    /// <param name="containers">The stack's count.</param>
    /// <param name="hasKey">The codex lookup.</param>
    public InfusePlan Plan(string elementItemId, int elementsHave, string containerItemId, int containers, Func<string, bool> hasKey)
    {
        if (!this.IsContainer(containerItemId))
            return new InfusePlan(null, 0, 0, 0, InfuseProblem.NotInfusable);
        if (this.registry.SubstanceForItem(elementItemId) is null && this.registry.PrimeForItem(elementItemId) is null)
            return new InfusePlan(null, 0, 0, 0, InfuseProblem.NotInfusable);

        VialRow? vial = this.VialFor(elementItemId);
        if (vial is null)
            return new InfusePlan(null, 0, 0, 0, InfuseProblem.NoVialForm);
        if (!Ids.QualifyItem(vial.Container).Equals(containerItemId, StringComparison.OrdinalIgnoreCase))
            return new InfusePlan(vial, 0, 0, 0, InfuseProblem.WrongContainer, RightContainer: Ids.QualifyItem(vial.Container));
        if (!Known(elementItemId, hasKey))
            return new InfusePlan(vial, 0, 0, 0, InfuseProblem.NotKnown);

        int per = Math.Max(1, vial.ElementCount);
        int want = Math.Max(0, containers);
        int need = want * per;
        if (elementsHave < need)
            return new InfusePlan(vial, 0, 0, 0, InfuseProblem.Short, Short: need - elementsHave);
        return new InfusePlan(vial, want, need, want, InfuseProblem.None);
    }
}
