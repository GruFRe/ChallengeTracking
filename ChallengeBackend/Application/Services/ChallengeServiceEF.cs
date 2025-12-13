using ChallengeBackend.Applikation.Interfaces;
using ChallengeBackend.Dtos.Challenge;
using ChallengeBackend.Infrastructure;
using ChallengeBackend.Models;
using ChallengeBackend.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ChallengeBackend.Applikation.Services;

public class ChallengeServiceEF: IChallengeService
{
    private readonly ApplicationDbContext _db;

    public ChallengeServiceEF(ApplicationDbContext db)
    {
        _db = db;
    }
    public async Task<IEnumerable<ChallengeResponseDto>> ListAsync()
    {
        // Get all challenges
        var resultChallengeList = await _db.Challenges.ToListAsync();
        
        // get selected Data and assign it to DTO with positional args
        var resultDtoList = resultChallengeList.Select(challenge => new ChallengeResponseDto(
            challenge.ChallengeId,
            challenge.Name,
            challenge.Description,
            challenge.Amount,
            challenge.StartDate,
            challenge.EndDate,
            challenge.Status,
            challenge.Visibility
        ));
        // return result
        return resultDtoList;
    }
    public async Task<ChallengeResponseDto?> GetAsync(Guid id)
    {
        var result = await _db.Challenges.FirstOrDefaultAsync(c => c.ChallengeId == id);
        
        if(result == null) return null;
        
        // assign again with positional args
        return new ChallengeResponseDto (
            result.ChallengeId,
            result.Name,
            result.Description,
            result.Amount,
            result.StartDate,
            result.EndDate,
            result.Status,
            result.Visibility
        );
    }

    public async Task<ChallengeResponseDto> CreateAsync(ChallengeCreateDto dto)
    {
        // Create new Challenge and assign values from DTO
        var challengeToAdd = new Challenge
        {
            OwnerId = dto.OwnerId,
            Name = dto.Name,
            Description = dto.Description,
            Amount = dto.Amount,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Status = dto.Status,
            Visibility = dto.Visibility
        };

        // Save in DB and return
        await _db.Challenges.AddAsync(challengeToAdd);

        // Create another DTO and assign values from newly created Challenge to return
        return new ChallengeResponseDto(
            challengeToAdd.ChallengeId,
            challengeToAdd.Name,
            challengeToAdd.Description,
            challengeToAdd.Amount,
            challengeToAdd.StartDate,
            challengeToAdd.EndDate,
            challengeToAdd.Status,
            challengeToAdd.Visibility
        );
    }

    public async Task<ChallengeResponseDto?> UpdateAsync(Guid id, ChallengeUpdateDto dto)
    {
        // search for item
        var result = await _db.Challenges.FirstOrDefaultAsync(c => c.ChallengeId == id);

        // early return if nothing i found
        if(result == null) return null;

        // assign values wich are not null
        if(!String.IsNullOrEmpty(dto.Name)) result.Name = dto.Name;
        if(!String.IsNullOrEmpty(dto.Description)) result.Description = dto.Description;
        if(dto.Amount != null) result.Amount = (int)dto.Amount;

        if(dto.StartDate != null) result.StartDate = (DateTime)dto.StartDate;
        if(dto.EndDate != null) result.EndDate = (DateTime)dto.EndDate;

        if(dto.Status != null) result.Status = (Status)dto.Status;
        if(dto.Visibility != null) result.Visibility = (Visibility)dto.Visibility;

        // save to db
        await _db.SaveChangesAsync();
        
        // return DTO again
        return new ChallengeResponseDto(
            result.ChallengeId,
            result.Name,
            result.Description,
            result.Amount,
            result.StartDate,
            result.EndDate,
            result.Status,
            result.Visibility
        );
    }

    public async Task<bool?> DeleteAsync(Guid id)
    {
        // search Item
        var result = await _db.Challenges.FindAsync(id);

        // early return
        if(result == null) return false;
    
        // delete result from db
        _db.Challenges.Remove(result);
    
        // save to DB and return true
        await _db.SaveChangesAsync();
        return true;
    }
}
