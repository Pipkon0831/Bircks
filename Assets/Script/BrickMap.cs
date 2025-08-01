using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrickMap : MonoBehaviour
{

    float wide = 1.3f;
    float leng = 1.1f;

    int row = 26;
    int col = 8;

    GameObject Bricks;

    private void Start()
    {


        Bricks = Resources.Load<GameObject>("Brick-Red");

        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < col; j++)
            {
                GameObject cloneBricks = Instantiate(Bricks);
                cloneBricks.transform.SetParent(transform);
                cloneBricks.transform.position += new Vector3(wide * i + wide * 0.02f * i - 5f , leng * j + leng * 0.02f * j - 2.5f, 0);
            }
        }
    }


    private void Update()
    {

    }

}



