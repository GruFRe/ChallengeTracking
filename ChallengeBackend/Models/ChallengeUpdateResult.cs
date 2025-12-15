// Helper Modell for ChallengeUpdateAsync FN to handle results properly

using ChallengeBackend.Models.Enums;

namespace ChallengeBackend.Models;

// with primary Constructor
public class ChallengeUpdateResult<T>(ChallengeUpdateStatus status, T? data)
{
    public ChallengeUpdateStatus Status {get; set;} = status;
    public T? Data {get; set;} = data;
}