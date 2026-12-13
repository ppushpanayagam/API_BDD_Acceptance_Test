Feature: Verify Add New User scenarios

    Background: 
    Given the user is authenticated
    
    Scenario: Successfully add a new user with valid details
        Given the add new user request set with valid details
        When the add new user request is called
        Then the response status code should be 200