using System.Device.I2c;
using Iot.Device.CharacterLcd;
using System.Globalization;

Console.WriteLine("Displaying current time. Press any key to end.");

I2cConnectionSettings connectionSettings = new(busId: 1, deviceAddress: 0x27);

using I2cDevice i2c = I2cDevice.Create(settings: connectionSettings);

using Lcd1602 lcd = new(device: i2c, uses8Bit: false);   // or Lcd2004        

lcd.BacklightOn = true;

lcd.SetCursorPosition(left: 0, top: 0);

lcd.Write(DateTime.Now.ToString(format: "d", new CultureInfo("de-DE")));

while (!Console.KeyAvailable) 
{
  lcd.SetCursorPosition(0,1);

  lcd.Write(DateTime.Now.ToString(format: "T", new CultureInfo("de-DE")));

  Thread.Sleep(1000);
}

lcd.Clear();

lcd.BacklightOn = false;