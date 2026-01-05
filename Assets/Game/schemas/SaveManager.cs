using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FbsTest;
using FlatBuffers;
using System.Linq;
using System.IO;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;

    string path = "/SaveExample" + ".fbstest";

    public int coin;
    public int diamond;

    void Start()
    {
        if (instance)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            Load();
        }
    }

    void OnApplicationQuit()
    {
        Save();
    }

    void Load()
    {
        ByteBuffer loader = new(File.ReadAllBytes(Application.dataPath + path));
        UserData loadData = UserData.GetRootAsUserData(loader);

        coin = loadData.Coin;
        diamond = loadData.Diamond;

        Debug.Log("Loaded: userdata");
    }

    void Save()
    {
        FlatBufferBuilder saver = new(1);

        Offset<UserData> userDataOffset = new Offset<UserData>();

        userDataOffset = UserData.CreateUserData(saver, coin, diamond);

        UserData.StartUserData(saver);
        UserData.AddCoin(saver, coin);
        UserData.AddDiamond(saver, diamond);
        Offset<UserData> saveData = UserData.EndUserData(saver);

        saver.Finish(saveData.Value);

        byte[] buffer = saver.SizedByteArray();
        File.WriteAllBytes(Application.dataPath + path, buffer);

        Debug.Log("wrote " + saver.Offset + "byes to " + path);
    }
}
