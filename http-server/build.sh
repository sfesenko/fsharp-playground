#!/bin/bash


# dotnet publish -c Release -r linux-x64  --self-contained -p:PublishSingleFile=true -p:PublishTrimmed=true -o ./publish


dotnet publish \
  -c Release \
  -r linux-x64 \
  --self-contained \
  -p:PublishSingleFile=true \
  -p:PublishTrimmed=true \
  -p:PublishAot=true \
  -o ./publish

