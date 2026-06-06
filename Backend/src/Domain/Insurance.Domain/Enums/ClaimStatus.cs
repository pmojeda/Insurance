namespace Insurance.Domain.Enums;

// Estado del flujo de un siniestro/reclamo.
public enum ClaimStatus
{
    Created = 0,
    UnderReview = 1,
    Approved = 2,
    Rejected = 3
}

