using System.Device.Gpio;
using System.Device.I2c;
using System.Globalization;
using Iot.Device.CharacterLcd;
using Iot.Device.Pcx857x;

Console.WriteLine("Displaying current time. Press Ctrl+C to end.");
CultureInfo germanCulture = new CultureInfo("de-DE");

using I2cDevice i2c = I2cDevice.Create(new I2cConnectionSettings(1, 0x27));

using var driver = new Pcf8574(i2c);

// using var lcd = new Lcd2004(registerSelectPin: 0, 
//                         enablePin: 2, 
//                         dataPins: new int[] { 4, 5, 6, 7 }, 
//                         backlightPin: 3, 
//                         backlightBrightness: 0.1f, 
//                         readWritePin: 1, 
//                         controller: new GpioController(PinNumberingScheme.Logical, driver));

using var lcd = new Lcd1602(registerSelectPin: 0,
                        enablePin: 2,
                        dataPins: [4, 5, 6, 7],
                        backlightPin: 3,
                        backlightBrightness: 0,
                        readWritePin: 1,
                        controller: new GpioController(PinNumberingScheme.Logical, driver) );                        
             

int currentLine = 0;

lcd.BacklightOn = true;

lcd.SetCursorPosition(0,0);
lcd.Write("Hello, World!");

lcd.SetCursorPosition(0,1);
lcd.Write(DateTime.Now.ToString(germanCulture));
Thread.Sleep(2000);
lcd.Clear();
lcd.BacklightOn = false;

// while (true)
// {
//     lcd.Clear();
//     lcd.BacklightOn = false;
//     lcd.SetCursorPosition(0,currentLine);
//     lcd.Write(DateTime.Now.ToString(germanCulture));
//    // currentLine = (currentLine == 3) ? 0 : currentLine + 1; 
//     Thread.Sleep(1000);
// }