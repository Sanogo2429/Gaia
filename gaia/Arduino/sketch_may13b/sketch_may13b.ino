#include <DHT.h>

#define DHTPIN 2
#define DHTTYPE DHT11

#define FAN_RELAY_PIN 4        // Relais ventilateur
#define PUMP_RELAY_PIN 8       // Relais pompe
#define LIGHT_RELAY_PIN 5      // Relais lampe

#define TEMP_THRESHOLD 25       // °C
#define HUMIDITY_THRESHOLD 500  // Seuil sol sec (ajuste selon ton capteur)
#define LIGHT_THRESHOLD 400     // Seuil obscurité (ajuste selon ton capteur)

DHT dht(DHTPIN, DHTTYPE);

void setup() {
  Serial.begin(9600);
  dht.begin();

  pinMode(FAN_RELAY_PIN, OUTPUT);
  pinMode(PUMP_RELAY_PIN, OUTPUT);
  pinMode(LIGHT_RELAY_PIN, OUTPUT);

  digitalWrite(FAN_RELAY_PIN, LOW);   // Ventilateur OFF
  digitalWrite(PUMP_RELAY_PIN, LOW);  // Pompe OFF
  digitalWrite(LIGHT_RELAY_PIN, LOW); // Lampe OFF

  Serial.println(">> Système lancé");
}

void loop() {
  int humiditeSol = analogRead(A0);
  int luminosite = analogRead(A1);
  float temperature = dht.readTemperature();

  if (!isnan(temperature)) {
    // Affichage Moniteur Série
    Serial.print("H:");
    Serial.print(humiditeSol);
    Serial.print(";L:");
    Serial.print(luminosite);
    Serial.print(";T:");
    Serial.print(temperature);

    // Ventilateur
    if (temperature >= TEMP_THRESHOLD) {
      digitalWrite(FAN_RELAY_PIN, HIGH);
      Serial.print(" >> Ventilateur ON");
    } else {
      digitalWrite(FAN_RELAY_PIN, LOW);
      Serial.print(" >> Ventilateur OFF");
    }

    // Pompe
    if (humiditeSol >= HUMIDITY_THRESHOLD) {
      digitalWrite(PUMP_RELAY_PIN, HIGH);
      Serial.print(" | Pompe ON");
    } else {
      digitalWrite(PUMP_RELAY_PIN, LOW);
      Serial.print(" | Pompe OFF");
    }

    // Lampe
    if (luminosite <= LIGHT_THRESHOLD) {
      digitalWrite(LIGHT_RELAY_PIN, HIGH);
      Serial.println(" | Lampe ON");
    } else {
      digitalWrite(LIGHT_RELAY_PIN, LOW);
      Serial.println(" | Lampe OFF");
    }

  } else {
    Serial.println("Erreur capteur température");
  }

  delay(1000);
}
