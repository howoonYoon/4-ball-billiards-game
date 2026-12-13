using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Line : MonoBehaviour
{
    public Turn turn;

    int onkey = 0;
    
    public whiteball WHITEBALL;
    public yellowball YELLOWBALL;
    
    
    public LineRenderer PLS;
    // Start is called before the first frame update
    void Start()
    {
        turn = GameObject.Find("GameObject").GetComponent<Turn>();
        PLS = GetComponent<LineRenderer>();
        WHITEBALL = GameObject.Find("whiteball").GetComponent<whiteball>();
        YELLOWBALL = GameObject.Find("yellowball").GetComponent<yellowball>();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (turn.a==false) //하얀공
        {   
            PLS.enabled = true;
            if (onkey == 0)
            {   
                Vector3 thispos = GetComponent<Transform>().position;
                thispos = WHITEBALL.GetComponent<Transform>().position;
                GetComponent<Transform>().position = thispos;
                onkey++;

            }
            Vector3 cameraPos = Camera.main.transform.position;
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, cameraPos.z));
            Vector3 target = new Vector3(mousePos.x, mousePos.y, -0.5f);
            transform.LookAt(target);                                                         //마우스 위치에 따라 Line 위치 변경

            if(WHITEBALL.power>=5) //공을 치면
            {
                
                PLS.enabled=false; // LINE 사라짐
                onkey = 0;
            }
           
        }
        else if(turn.a==true) //노란공
        {   
             PLS.enabled = true;
            if (onkey == 0)
            {
               
                Vector3 thispos = GetComponent<Transform>().position;
                thispos = YELLOWBALL.GetComponent<Transform>().position;
                GetComponent<Transform>().position = thispos;
                onkey++;                                        //처음 위치값 설정

            }
            Vector3 cameraPos = Camera.main.transform.position;
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, cameraPos.z));
            Vector3 target = new Vector3(mousePos.x, mousePos.y, -0.5f);
            transform.LookAt(target);                                           //마우스 위치에 따라 Line위치 변경
            if (YELLOWBALL.power >= 5)       //공을 치면
            {
                onkey = 0;


                PLS.enabled = false;       //Line 사라짐
            }
            
            
        }
    }
}
