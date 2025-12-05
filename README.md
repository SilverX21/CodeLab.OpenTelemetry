# Open Telemetry

Open Telemetry is a way to check states about your application, like RAM and CPU usage, errors, etc.
For it, let's first setup our project to use Open Telemetry.

1- Install these packages: 
	- `OpenTelemetry.Extensions.Hosting` 
	- `OpenTelemetry.Instrumentation.AspNetCore`
	- `OpenTelemetry.Exporter.Console`
2- Then we create a meter so we can get this information. Let's create a class called `WeatherMeter` and we will add two properties:
	- Meter -> will have information about our metrics
	- ReadsCounter -> will have inmformation about how many times it is read 