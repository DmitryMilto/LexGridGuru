#!/bin/bash
set -e # exit immediately on any errors 
cd "$(dirname "$0")" # set script's directory as working directory 
protoc \
--proto_path=. \
--csharp_out=. \
Levels.proto \
Saves.proto \
CurrentLevelProgress.proto \
DailyChallenge.proto \
Leaderboard.proto \
User.proto \
CpaAnalyticsData.proto \

cd .. 
mkdir -p Generated/Protobuf
mv Protobuf/Levels.cs Generated/Protobuf/Levels_generated.cs
mv Protobuf/Saves.cs Generated/Protobuf/Saves_generated.cs
mv Protobuf/CurrentLevelProgress.cs Generated/Protobuf/CurrentLevelProgress_generated.cs
mv Protobuf/DailyChallenge.cs Generated/Protobuf/DailyChallenge_generated.cs
mv Protobuf/CpaAnalyticsData.cs Generated/Protobuf/CpaAnalyticsData_generated.cs

mv Protobuf/Leaderboard.cs Generated/Protobuf/Leaderboard_generated.cs
mv Protobuf/User.cs Generated/Protobuf/User_generated.cs
