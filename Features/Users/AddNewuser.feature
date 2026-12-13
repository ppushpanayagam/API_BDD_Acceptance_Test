@regression
Feature: Verify Add New User scenarios

    Background: 
    Given the user is authenticated
    
    Scenario: Successfully add a new user with valid details
        Given the add new user request set with valid details
        When the add new user request is called
        Then the response status code should be 201
            And the response should have id for created user
            And the response should have created user details
      
            #And the created user should be retrieved by Id   ---> Not Possible with this Mock API
            
    Scenario: Failed to add a new user with invalid endpoint
        Given the add new user request set with valid details
        When the add new user request is called with invalid endpoint
        Then the response status code should be 404