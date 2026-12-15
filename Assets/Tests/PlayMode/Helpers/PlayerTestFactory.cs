using System;
using UnityEngine;

public static class PlayerTestFactory
{
    public static GameObject CreatePlayer(Vector3 position)
    {
        //Load the player prefab from the Resources folder
       GameObject prefab = Resources.Load<GameObject>("Player");
       //Check if the prefab was loaded successfully
       if(prefab == null)
       {throw new InvalidOperationException("Player prefab could not be loaded");}
       //Create the object from the prefab
       return UnityEngine.Object.Instantiate(prefab, position, Quaternion.identity);

    }

    public static GameObject CreateGround()
    {
        //Get the layer index for the "Ground" layer
        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer == -1)
        {
            throw new InvalidOperationException(
                "Ground layer does not exist."
            );
        }
        //Create ground object
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        //Ground properties
        ground.name = "TestGround";
        ground.layer = groundLayer;
        ground.transform.position = new Vector3(0f, -0.5f, 0f);
        ground.transform.localScale = new Vector3(10f, 1f, 10f);
        return ground;

    }

}