using CommBank.Controllers;
using CommBank.Services;
using CommBank.Models;
using CommBank.Tests.Fake;
using Microsoft.AspNetCore.Mvc;

namespace CommBank.Tests;

public class GoalControllerTests
{
    private readonly FakeCollections collections;

    public GoalControllerTests()
    {
        collections = new();
    }

    [Fact]
    public async void GetAll()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        var result = await controller.Get();

        // Assert
        var index = 0;
        foreach (Goal goal in result)
        {
            Assert.IsAssignableFrom<Goal>(goal);
            Assert.Equal(goals[index].Id, goal.Id);
            Assert.Equal(goals[index].Name, goal.Name);
            // Verify icon persistence in the list
            Assert.Equal(goals[index].Icon, goal.Icon);
            index++;
        }
    }

    [Fact]
    public async void Get()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();
        IGoalsService goalsService = new FakeGoalsService(goals, goals[0]);
        IUsersService usersService = new FakeUsersService(users, users[0]);
        GoalController controller = new(goalsService, usersService);

        // Act
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        var result = await controller.Get(goals[0].Id!);

        // Assert
        Assert.IsAssignableFrom<Goal>(result.Value);
        Assert.Equal(goals[0], result.Value);
        Assert.Equal(goals[0].Icon, result.Value?.Icon); // Verify icon
        Assert.NotEqual(goals[1], result.Value);
    }

    [Fact]
    public async Task GetForUser()
    {
        // Arrange
        var goals = collections.GetGoals();
        var users = collections.GetUsers();

        // 1. Pick the first goal and use its UserId to ensure we have a match
        var firstGoal = goals[0];
        var targetUserId = firstGoal.UserId;

        // 2. Identify all goals in the collection that belong to this user
        var expectedGoals = goals.Where(g => g.UserId == targetUserId).ToList();
        
        // 3. Find the actual User object for this ID
        var targetUser = users.FirstOrDefault(u => u.Id == targetUserId) ?? users[0];

        IGoalsService goalsService = new FakeGoalsService(goals, firstGoal);
        IUsersService usersService = new FakeUsersService(users, targetUser);
        GoalController controller = new(goalsService, usersService);

        // Act
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        controller.ControllerContext.HttpContext = httpContext;
        
        // Call the route with the specific User ID
        var result = await controller.GetForUser(targetUserId!);

        // Assert
        var actionResult = Assert.IsAssignableFrom<IEnumerable<Goal>>(result);
        var resultList = actionResult.ToList();

        // Now Actual should be 3 and Expected should be 3
        Assert.Equal(expectedGoals.Count, resultList.Count);
        
        for (int i = 0; i < expectedGoals.Count; i++)
        {
            Assert.Equal(expectedGoals[i].Id, resultList[i].Id);
            Assert.Equal(expectedGoals[i].UserId, resultList[i].UserId);
            // This verifies your Task 1-3 work!
            Assert.Equal(expectedGoals[i].Icon, resultList[i].Icon);
        }
    }
}