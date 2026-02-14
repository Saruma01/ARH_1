Цель лабораторной работы:
Ввод диапазона IP-адресов.
На основании парсинга этого диапазона рассчитать следующие параметры сети:
а. Адрес сети
б. broadcast адрес
в. MAC-адрес вашего узла сети
г. Маску сети
Алгоритм поиска маски на C#:
IPAddress beginIP - начальный ip-адрес
IPAddress endIP - конечный ip-адрес
--------------------------------
var begin = beginIP.GetAddressBytes();
var end = endIP.GetAddressBytes();
byte[] mask = new byte[4];
--------------------------------
bool edge = false;
 for(int i=0; i<4; i++)
  for(byte b=128; b>=1; b/=2){
    if(!edge && (begin[i]&b)==end[i]&b)) {
      mask[i]|=b;
    }
    else{
     edge=true;
     mask[i]=(byte)(mask[i]&~b);
    }
}
Необходимо написать программу с GUI, не консольное приложение.
