using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO.Ports;
using System;


public class yellowball : MonoBehaviour {

    Rigidbody rigid;
 
    int onkey = 0;
    float time = 0;
    int timekey = 0;
   
    public int power = 0;          // 공 치는 세기
    int Lock = 0; //serial키가 더이상 커지지 못하게 제어
   

    

    bool crashWkey = false; //흰 공이 맞았는지 여부

    public Turn turn;

    public Collision Wball;
    public Collision Rball1;
    public Collision Rball2;

    bool R1Key = false;  //빨간공 1이 맞았는지 여부
    bool R2Key = false;  // 빨강공 2가 맞았는지 여부

    bool success = false; // 빨강공 1,2 모두 맞았는지 여부
    SerialPort sp = new SerialPort("COM4", 115200);

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("redball1"))
        {
            R1Key = true;

        }
        if (collision.gameObject.CompareTag("redball2"))
        {
            R2Key = true;
        }
        if (collision.gameObject.CompareTag("whiteball"))
        {
            crashWkey = true;
        }

        if (R1Key && R2Key == true)
        {
            success = true;

        }

    }


    // Start is called before the first frame update
    public void Start()
    {   
        rigid = GetComponent<Rigidbody>();
        turn = GameObject.Find("GameObject").GetComponent<Turn>();
        
    }

    // Update is called once per frame
    public void Update()
    {   if (!sp.IsOpen&&turn.a==true)
        {
            sp.Open();
            sp.ReadTimeout = 1;
        }
            if (turn.a==true)
            {
                try
                {
                    string value1 = sp.ReadLine();

                    int intTemp1 = Convert.ToInt32(value1); //int로 형 변환
                    
                    if (intTemp1 >= 5 && Lock == 0)
                    {
                        power = intTemp1;
                        Lock++;
                    print("Y:"+power);
                    }
                }
                catch (System.Exception)
                {

                }
            }
        

        if (turn.a == true&&power>=5)
        {
            
                onkey++;
                timekey++;
            if (onkey == 1)
            {
                Vector3 cameraPos = Camera.main.transform.position;
                Vector3 mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, cameraPos.z));
                rigid.AddForce(new Vector3(mousePos.x - GetComponent<Transform>().position.x, mousePos.y - GetComponent<Transform>().position.y, 0).normalized * power, ForceMode.Impulse);
                onkey++;


            }
            if (timekey == 1)
            {
                time += Time.deltaTime;
               
                
                if (time >= 15)
                {
                    if (crashWkey == true) //실패: 노란공에 맞은 경우
                    {
                       
                        sp.Close();
                        
                        
                       
                            turn.a = false;
                            timekey = 0;
                            onkey = 0;
                            time = 0;
                           
                            power = 0;
                            Lock = 0;






                            crashWkey = false;
                            R1Key = false;
                            R2Key = false;
                            success = false;
                          
                        
                    }
                    else if (crashWkey == false && success == false)// 실패: 노란공에는 안 맞았지만 두개의 빨간 공을 모두 맞히지는 못한 경우
                    {
                       
                        sp.Close();
                       
                        

                       
                            turn.a = false;
                            timekey = 0;
                            onkey = 0;
                            time = 0;
                         
                            power = 0;
                            Lock = 0;






                            crashWkey = false;
                            R1Key = false;
                            R2Key = false;
                            success = false;
                           
                        
                    }
                    else if (crashWkey == false && success == true) //성공:노란공에도 안맞고 두개의 빨간공에 모두 맞은 경우
                    {
                        
                        

                       
                            turn.a = true;
                            timekey = 0;
                            onkey = 0;
                            time = 0;
                          
                            power = 0;
                            Lock = 0;






                            crashWkey = false;
                            R1Key = false;
                            R2Key = false;
                            success = false;
                       
                        sp.WriteLine("Y");
                        sp.DiscardOutBuffer();


                        sp.Close();
                        
                        

                    }
               
                }
                timekey = 0;
            }
               
            }

        }
    }

