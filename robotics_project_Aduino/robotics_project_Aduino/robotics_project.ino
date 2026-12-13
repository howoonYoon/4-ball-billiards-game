 #include <LiquidCrystal.h>
#include "pitches.h"

LiquidCrystal lcd(2,3,4,5,6,7);


int song[ ] = { NOTE_G4, NOTE_E5, NOTE_D5, NOTE_C5, NOTE_G4, 0, // 솔미레도솔(쉼표)
NOTE_G4, NOTE_E5, NOTE_D5, NOTE_C5, NOTE_A4, 0, // 솔미레도라(쉼표)
NOTE_A4, NOTE_F5, NOTE_E5, NOTE_D5, NOTE_B4, 0, // 라파미레시(쉼표)
NOTE_G5, NOTE_G5, NOTE_F5, NOTE_D5, NOTE_E5, NOTE_C5, 0 }; // 솔솔파레미도(쉼표)

// 징글벨 첫 소절 연주시간
int time[ ] = { 250, 250, 250, 250, 750, 250, // 8분음표 = 250ms
250, 250, 250, 250, 750, 250,
250, 250, 250, 250, 750, 250,
250, 250, 250, 250, 500, 250, 250 };

int FSR_Pin = A0; //analog pin 0
int key=0;
int W_score=00;
int Y_score=00;
char data;
int pushButton=8;
int st=0;
const int buzzer=13;



void setup() {
  Serial.begin(115200);
  lcd.begin(16,2);
  pinMode(pushButton,INPUT);
  pinMode(buzzer,OUTPUT);
 
}

void loop() {
 int buttonState=digitalRead(pushButton);
if(st==1){
    W_score=0;
    Y_score=0;
    st=0;
    }
  if(buttonState==HIGH){
    
    st=1-st;
  }  

  if(Serial.available())
  {
    data=Serial.read();
    if(data=='W')
    {
      W_score+=10;
      digitalWrite(buzzer,HIGH); 
      delay(100);
      digitalWrite(buzzer,LOW);
      delay(100);
    }
    else if(data=='Y')
    {
      Y_score+=10;
      digitalWrite(buzzer,HIGH); 
      delay(100);
      digitalWrite(buzzer,LOW);
      delay(100);
      
    }
  }
  
  lcd.clear();
  lcd.setCursor(0,0);
  lcd.print("W:");
  lcd.print(W_score);
  lcd.setCursor(0,1);
  lcd.print("Y:");
  lcd.print(Y_score);
  int FSRReading = analogRead(FSR_Pin);
  if(FSRReading<300)
  {
    key=1;
  Serial.println(key);
  delay(50);
  }
if(FSRReading>300)
{ 
  int i =map(FSRReading,600,930,2,95);
  if(i>5)
  {
  Serial.println(i);
  delay(50);
  }
}

  key=0;

  if(W_score==50||Y_score==50)
    {
       if(W_score==50)
       {
       lcd.clear();
       lcd.setCursor(0,0);
       lcd.print("White Win");
       }
      else if(Y_score==50)
      {
         lcd.clear();
       lcd.setCursor(0,0);
       lcd.print("Yellow Win");
      }
       
      int i;
pinMode(buzzer, OUTPUT); // PIEZO 버저핀은 출력
delay(3000); // 카드를 열고 3초후에 연주 시작
for (i=0; i<25; i++) // 연주 길이만큼 숫자 조정
{
tone(buzzer, song[i], time[i]); // 배열순으로 노래 재생
delay(time[i]);
}
       W_score=0;
       Y_score=0;
       lcd.clear();
    }
}
