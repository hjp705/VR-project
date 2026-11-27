
const int joystickX = A0;
const int joystickY = A1;
const int ledPin = 4;

unsigned long lastSend = 0;
String command = "";

void setup() {
    Serial.begin(115200);

    pinMode(ledPin, OUTPUT);
    digitalWrite(ledPin, LOW);
}

void loop() {
    // Arduino -> Unity
    if (millis() - lastSend >= 20) {
        lastSend = millis();

        int x = analogRead(joystickX);
        int y = analogRead(joystickY);

        Serial.print("JOY:");
        Serial.print(x);
        Serial.print(",");
        Serial.println(y);
    }

    // Unity -> Arduino
    while (Serial.available() > 0) {
        char c = Serial.read();

        if (c == '\n') {
            command.trim();

            if (command == "LED:1") {
                digitalWrite(ledPin, HIGH);
            }
            else if (command == "LED:0") {
                digitalWrite(ledPin, LOW);
            }

            command = "";
        }
        else if (command.length() < 32) {
            command += c;
        }
    }
}
