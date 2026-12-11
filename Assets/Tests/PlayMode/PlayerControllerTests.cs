
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

public class PlayerControllerTests : InputTestFixture
{
    private GameObject player;
    private GameObject ground;

    [SetUp]
    public override void Setup()
    {
        base.Setup();
        player = PlayerTestFactory.CreatePlayer(new Vector3(0f, 1f, 0f));
    }

    [TearDown]
    public override void TearDown()
    {
        if(player != null)
        {
            Object.Destroy(player);
        }
        if(ground != null)
        {
            Object.Destroy(ground);
        }

        base.TearDown();
    }

    [UnityTest]
    public IEnumerator Player_PerformsInitialJump_WhenSpaceIsPressed()
    {
        ground = PlayerTestFactory.CreateGround();
        var keyboard = InputSystem.AddDevice<Keyboard>();
        //Waits for the initial state of physics to be set up
        yield return new WaitForFixedUpdate();
        //Waits for the ground detection to be set up
        yield return new WaitForFixedUpdate();

        Press(keyboard.spaceKey);
        //Waits for the input to be processed
        yield return new WaitForFixedUpdate();
        //Waits for the jump to be performed
        yield return new WaitForFixedUpdate();

        Rigidbody rb = player.GetComponent<Rigidbody>();
        Assert.Greater(rb.linearVelocity.y, 0f, "Player did not jump when space was pressed.");
    }
}
