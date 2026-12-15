
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

public class PlayerControllerTests : InputTestFixture
{
    private GameObject player;
    private GameObject ground;
    private const int MaxWaitFrames = 300;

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

    [UnityTest]
    public IEnumerator Player_PreventsThirdJump_BeforeLanding()
    {
        ground = PlayerTestFactory.CreateGround();
        var keyboard = InputSystem.AddDevice<Keyboard>();

        //Waits for the initial state of physics to be set up
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        //First jump
        Press(keyboard.spaceKey);

        //Waits for the input to be processed
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        //Second jump
        Release(keyboard.spaceKey);
        Press(keyboard.spaceKey);

        //Waits for the input to be processed
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        //Assert that the player jumped twice
        Rigidbody rb = player.GetComponent<Rigidbody>();
        Assert.Greater(rb.linearVelocity.y, 0f, 
        "Player should perform the second jump when Space is pressed again.");

        //Wait for the player to start falling down
        yield return WaitForPlayerToDescend();

        //Third jump attempt
        Release(keyboard.spaceKey);
        Press(keyboard.spaceKey);

        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();

        //Assert that the player did not jump a third time
        Assert.Less(rb.linearVelocity.y, 0f, "The player performed a third jump before landing.");
        
    }

    private bool IsPlayerDescending()
        {
            Rigidbody rb = player.GetComponent<Rigidbody>();
            return rb.linearVelocity.y < 0f;
        }

    private IEnumerator WaitForPlayerToDescend()
    {
        int framesWaited = 0;
        while (!IsPlayerDescending() && framesWaited < MaxWaitFrames)
        {
            framesWaited++;
            yield return null;
        }

        Assert.IsTrue(IsPlayerDescending(), "The player didn't start descending within the allowed time");
    }
}
