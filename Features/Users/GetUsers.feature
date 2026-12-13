@regression
Feature: Verify Get Users Scenarios

    Background: 
        Given the user is authenticated

    Scenario: Successfully get all the users
        When the get users request is called
        Then there should be 6 users with "Red" hair
        
    Scenario: Failed to get all the users with invalid endpoint
        When the get users request is called with invalid endpoint
        Then the response status code should be 404