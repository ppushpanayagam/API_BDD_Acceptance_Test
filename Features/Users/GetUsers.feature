@regression
Feature: Verify Get Users Scenarios

    Scenario: Successfully get all the users
        When the get users request is called
        Then the response status code should be 200
            And there should be 6 users with "Red" hair
        
    Scenario: Failed to get all the users with invalid endpoint
        When the get users request is called with invalid endpoint
        Then the response status code should be 404