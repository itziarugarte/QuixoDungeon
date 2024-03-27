using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrashTalkerScript : MonoBehaviour
{
    private int timeOfInsult = 0;
    private int turnCounter = 0;
    private short timeInsulted = 3000;
    private bool isInsulted = false;

    // Start is called before the first frame update
    void Start()
    {
        GameObject.Find("DialogBox").GetComponent<Image>().enabled = false;
        GameObject.Find("TrashTalk(TMP)").GetComponent<TextMeshProUGUI>().enabled = false;
        GameObject.Find("TrashTalk(TMP)").GetComponent<TextMeshProUGUI>().text = "";
    }

    // Update is called once per frame
    void Update()
    {
        if (isInsulted)
        {
            timeOfInsult++;
            if(timeOfInsult >= timeInsulted)
                ClearInsult();
        }
    }

    private void ClearInsult()
    {
        GameObject.Find("DialogBox").GetComponent<Image>().enabled = false;
        GameObject.Find("TrashTalk(TMP)").GetComponent<TextMeshProUGUI>().enabled = false;
        GameObject.Find("TrashTalk(TMP)").GetComponent<TextMeshProUGUI>().text = "";
        isInsulted = false;
    }

    public void TurnCounter()
    {
        turnCounter++;

        if(turnCounter % 2 == 0)
        {
            string insult;
            if(turnCounter < 11)
            {
                insult = EarlyGameTrashTalk();
            }
            else if (turnCounter < 21)
            {
                insult = MidGameTrashTalk();
            }
            else
            {
                insult = LateGameTrashTalk();
            }
            GameObject.Find("DialogBox").GetComponent<Image>().enabled = true;
            GameObject.Find("TrashTalk(TMP)").GetComponent<TextMeshProUGUI>().enabled = true;
            GameObject.Find("TrashTalk(TMP)").GetComponent<TextMeshProUGUI>().text = insult;
            isInsulted = true;
            timeOfInsult = 0;
        }
    }

    public string EarlyGameTrashTalk()
    {
        string insult = new string("");
        int num = Random.Range(0,10);

        switch (num)
        {
            case 0:
                insult = "You are merely fit to clean the stables!";
                break;
            case 1:
                insult = "A fine move, if you were a lizard!";
                break;
            case 2:
                insult = "My hide can think faster than you!";
                break;
            case 3:
                insult = "Your strategy is as useful as a penguin's wings on the land. Not at all!"; //penguin game
                break;
            case 4:
                insult = "We begin a game of Cat and Mouse, where I am the Predator!";
                break;
            case 5:
                insult = "Are you sure about that move?";
                break;
            case 6:
                insult = "You're as fearsome as a fluffy bunny in a dragon's lair.";
                break;
            case 7:
                insult = "Let the games Begin!";
                break;
            case 8:
                insult = "Thou art a spud at your greatest!";
                break;
            case 9:
                insult = "Do you lack a backbone, you invertibrate?!";
                break;
        }

        return insult;
    }

    public string MidGameTrashTalk()
    {
        string insult = new string("");
        int num = Random.Range(0, 10);

        switch (num)
        {
            case 0:
                insult = "I am like a jaguar in the jungle, ready to strike on you, a helpless lizard!"; //jungle game
                break;
            case 1:
                insult = "I've met skeletons with more brains than you!";
                break;
            case 2:
                insult = "You seem to have made me a clear trail of iron to Victory!"; //railroad game
                break;
            case 3:
                insult = "From what I can see, you are as sharp as a spoon!";
                break;
            case 4:
                insult = "Your feeble attempts at winning are like a cat in the reigns of a steed. Useless!"; //bumper car game
                break;
            case 5:
                insult = "Are you sure about that move?";
                break;
            case 6:
                insult = "You play like a blacksmith whose hammer is two heavy for their hands!"; //blacksmith game
                break;
            case 7:
                insult = "You fit the same use as a peacock in a farmer's field! None!";
                break;
            case 8:
                insult = "I'd wager you spent a lot of time at a computer desk, Whatever that is!";
                break;
            case 9:
                insult = "Do you lack a backbone, you invertibrate?!";
                break;
        }

        return insult;
    }

    public string LateGameTrashTalk()
    {
        string insult = new string("");
        int num = Random.Range(0, 10);

        switch (num)
        {
            case 0:
                insult = "You're as intimidating as a kobold with a toothpick!";
                break;
            case 1:
                insult = "I once faced an adventurer who ran cross country. Even he couldn't outrun me!"; //matt ingalsbe
                break;
            case 2:
                insult = "You remind me much of a great pirate captain. If that captain was a fool and incapable!"; //pirate game
                break;
            case 3:
                insult = "I'd bet you're the kinda person to live in their parent's basement!";
                break;
            case 4:
                insult = "I'd bet you swing your sword like a newborn kangaroo!";
                break;
            case 5:
                insult = "Are you sure about that move?";
                break;
            case 6:
                insult = "\"You're boned!\", 'tis a message from my skeleton servants to you!";
                break;
            case 7:
                insult = "You think you are a stud, knave. You aren't even a scud!";
                break;
            case 8:
                insult = "Your bloodline is weak!"; //jack johnson
                break;
            case 9:
                insult = "Do you lack a backbone, you invertibrate?!";
                break;
        }

        return insult;
    }

}
