Feature: Verify Get Users Scenarios

    Background: 
        Given the user is authenticated

    Scenario: Successfully get all the users
        When the get users request is called
        Then the response status code should be 200
        
    Scenario: Failed to get all the users with invalid endpoint
        When the get users request is called
        Then the response status code should be 404