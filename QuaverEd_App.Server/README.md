# MayimaClark-QuaverEd-Vue-App

A Vue App to get, store, and display the top 100 starred GitHub C# repositories
using the GitHub Api

## Overview

This project shows how to make HTTP requests to the GitHub Api, manage JSON
responses, and structure a .NET application to properly display retrieved data

## Getting Started
Before spinning up the project, in order to properly return data from GitHub Api, 
update the githubToken found in GitHubRepoService.cs to a personal access token
for authentication to GitHub

### Prerequisites
* Powershell
* .NET SDK 8.0
* NodeJS
* Microsoft Visual Studio
* Visual Studio Code
* MySQL Server
* MySQL Workbench

### Installation and Running the Application
1. clone repository then navigate to project directory in powershell
2. restore dependencies and clean then build project in visual studio
3. in powershell within the quavered_app.client folder, run `npm install` then `npm run dev`
4. navigate to designated port and view project

## Usage
Once the application is running, it automatically send a request to the GitHub Api
to retrieve the necessary data. Once data has been properly returned to the
client, the top 100 starred repositories are displayed in a formatted list in
console. Each repository row has a designated View More button which displays
repository details when clicked, such as repository ID, owner username, and 
total star count
