using LaundryApp.Connection;
using LaundryApp.Repository;
using LaundryApp.Screens;
using LaundryApp.Services;

var db = new AppDbContext("Database/clothes.db");
var laundryRepository = new LaundryRepository(db);
var laundryService = new LaundryService(laundryRepository);

var screen = new MainScreen(laundryService);
screen.ShowUI();