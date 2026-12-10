# Core services

`HoneyGainCollector.Core/Service` owns `ImageCollector`, which resolves, extracts, and starts one image, and `BackgroundCollector`, which repeats the run and applies the retry interval. Both depend only on core interfaces and the base class library.
