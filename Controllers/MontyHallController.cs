using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

namespace MontyHallSimulator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MontyHallController : ControllerBase
    {
        [HttpPost("simulate")]
        public IActionResult Simulate([FromBody] Request request)
        {

            try
            {
                if (request.NoOfSimulations <= 0)
                {
                    return StatusCode(400, "Number of simulations must be greater than zero");
                }
                
                int wins = 0;
                var randomNo = new Random();
                for (int i = 0; i < request.NoOfSimulations; i++)
                {
                    int doorCar = randomNo.Next(3);
                    int playerChoice = randomNo.Next(3);

                    List<int> doorsToOpen = new List<int> { 0, 1, 2 };
                    doorsToOpen.Remove(playerChoice);
                    doorsToOpen.Remove(doorCar == playerChoice ? -1 : doorCar);

                    int doorOpened = doorsToOpen[randomNo.Next(doorsToOpen.Count)];

                    int finalChoice = playerChoice;
                    if (request.DoorSwitch)
                    {
                        finalChoice = new List<int> { 0, 1, 2 }.Where(d => d != playerChoice && d != doorOpened).First();
                    }

                    if (finalChoice == doorCar)
                    {
                        wins++;
                    }
                }

                var result = new Result
                {
                    NoOfWins = wins,
                    NoOfLosses = request.NoOfSimulations - wins
                };

                return Ok(result);
            }
            catch (Exception e)
            {
                return StatusCode(500, $"error occured: {e.Message}");
            }
        }
    }

}