using DatingBackend.Models;
using DatingBackend.Repository;
using DatingBackend.Dtos; 
using Microsoft.AspNetCore.Mvc;

namespace DatingBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchController : ControllerBase
    {
        private readonly IMatchRepository _matchRepository;

        public MatchController(IMatchRepository matchRepository)
        {
            _matchRepository = matchRepository;
        }

        [HttpPost("send-like")]
        public async Task<ActionResult<UserLike>> SendLikeAsync([FromBody] SendLikeRequest request)
        {
            try
            {
                var result = await _matchRepository.SendLikeAsync(request.LikerUserId, request.LikedUserId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error sending like: {ex.Message}");
            }
        }

        [HttpGet("likes/{likedUserId}")]
        public async Task<ActionResult<IEnumerable<UserLike>>> GetLikesAsync(int likedUserId)
        {
            try
            {
                var likes = await _matchRepository.GetLikeAsync(likedUserId);
                return Ok(likes);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error retrieving likes: {ex.Message}");
            }
        }

        [HttpGet("matches/{userId}")]
        public async Task<ActionResult<IEnumerable<Match>>> GetMatchesAsync(int userId)
        {
            try
            {
                var matches = await _matchRepository.GetMatchesAsync(userId);
                return Ok(matches);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error retrieving matches: {ex.Message}");
            }
        }

        [HttpPost("create-match")]
        public async Task<ActionResult<IEnumerable<Match>>> CreateMatchAsync([FromBody] CreateMatchRequest request)
        {
            try
            {
                var matches = await _matchRepository.CreateMatchAsync(request.LikerUserId, request.LikedUserId);
                return Ok(matches);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating match: {ex.Message}");
            }
        }

        [HttpDelete("unmatch")]
        public async Task<ActionResult<bool>> UnmatchAsync([FromBody] UnmatchRequest request)
        {
            try
            {
                var result = await _matchRepository.UnmatchAsync(request.UserId1, request.UserId2);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error unmatching: {ex.Message}");
            }
        }

        [HttpGet("check-match/{userId1}/{userId2}")]
        public async Task<ActionResult<bool>> CheckIfMatchedAsync(int userId1, int userId2)
        {
            try
            {
                var result = await _matchRepository.CheckIfMatchedAsync(userId1, userId2);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error checking match: {ex.Message}");
            }
        }

        [HttpGet("potential-matches/{userId}")]
        public async Task<ActionResult<IEnumerable<Users>>> GetPotentialMatchesAsync(int userId, [FromQuery] double maxDistance = 50)
        {
            try
            {
                var potentialMatches = await _matchRepository.GetPotentialMatchesAsync(userId, maxDistance);
                return Ok(potentialMatches);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error retrieving potential matches: {ex.Message}");
            }
        }

        [HttpGet("has-liked/{likerUserId}/{likedUserId}")]
        public async Task<ActionResult<bool>> HasUserLikedAsync(int likerUserId, int likedUserId)
        {
            try
            {
                var result = await _matchRepository.HasUserLikedAsync(likerUserId, likedUserId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error checking like status: {ex.Message}");
            }
        }
    }
}