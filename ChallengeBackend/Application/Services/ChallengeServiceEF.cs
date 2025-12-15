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
            challenge.OwnerId,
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
            result.OwnerId,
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
            challengeToAdd.OwnerId,
            challengeToAdd.Name,
            challengeToAdd.Description,
            challengeToAdd.Amount,
            challengeToAdd.StartDate,
            challengeToAdd.EndDate,
            challengeToAdd.Status,
            challengeToAdd.Visibility
        );
    }

    public async Task<ChallengeUpdateResult<ChallengeResponseDto>> UpdateAsync(Guid challengeId,Guid ownerId, ChallengeUpdateDto dto)
    {
        // search for item
        var searchResult = await _db.Challenges.FirstOrDefaultAsync(c => c.ChallengeId == challengeId);

        // early return if nothing i found
        if(searchResult == null) return new ChallengeUpdateResult<ChallengeResponseDto>(ChallengeUpdateStatus.NotFound, null);

        // Check for Ownership before 
        if(searchResult.OwnerId != ownerId) return new ChallengeUpdateResult<ChallengeResponseDto>(
            ChallengeUpdateStatus.Forbid, 
            null
        );

        // add other checks here

        // assign values wich are not null
        if(!String.IsNullOrEmpty(dto.Name)) searchResult.Name = dto.Name;
        if(!String.IsNullOrEmpty(dto.Description)) searchResult.Description = dto.Description;
        if(dto.Amount != null) searchResult.Amount = (int)dto.Amount;

        if(dto.StartDate != null) searchResult.StartDate = (DateTime)dto.StartDate;

        // Check for new EndDate, since new startdate already got assign only check this one
        if(dto.EndDate != null && dto.EndDate > searchResult.StartDate) searchResult.EndDate = (DateTime)dto.EndDate;

        if(dto.Status != null){
            
            // only allow going forward for now
            if(searchResult.Status == Status.Open && dto.Status == Status.Running && DateTime.Now >= searchResult.StartDate) 
                searchResult.Status = (Status)dto.Status;

            if(searchResult.Status == Status.Running && dto.Status == Status.Completed && DateTime.Now >= searchResult.EndDate ) 
                searchResult.Status = (Status)dto.Status;

        }

        if(dto.Visibility != null) searchResult.Visibility = (Visibility)dto.Visibility;

        // save to db
        await _db.SaveChangesAsync();
        
        // return DTO again
        ChallengeResponseDto responseData = new ChallengeResponseDto(
            searchResult.ChallengeId,
            searchResult.OwnerId,
            searchResult.Name,
            searchResult.Description,
            searchResult.Amount,
            searchResult.StartDate,
            searchResult.EndDate,
            searchResult.Status,
            searchResult.Visibility
        );

        // New Model to keep Logic inside and return somethign wich is handleable outside to give user feedback accordingly
        ChallengeUpdateResult<ChallengeResponseDto> result = new (ChallengeUpdateStatus.Succes, responseData);
        return result;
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
