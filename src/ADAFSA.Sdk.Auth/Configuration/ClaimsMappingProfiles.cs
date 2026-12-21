namespace ADAFSA.Sdk.Auth.Configuration;

/// <summary>Names of the built-in claims mapping profiles (SPEC-AUTH-004 section 11).</summary>
public static class ClaimsMappingProfiles
{
    /// <summary>Microsoft Entra ID, workforce tenant.</summary>
    public const string EntraWorkforce = "EntraWorkforce";

    /// <summary>Microsoft Entra External ID, customer tenant.</summary>
    public const string EntraCustomer = "EntraCustomer";
}
