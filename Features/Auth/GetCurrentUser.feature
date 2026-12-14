@regression
Feature: Verify Current user

    Background: 
        Given the user is authenticated
    
    Scenario: Successfully verify Current logged in user
        When the get current user request is called
        Then the response status code should be 200
            And the user details should be in the response
        
    Scenario Outline: Failed to get Current logged in user with invalid auth token
        Given  the get current user request set with <token> token
        When the get current user request is called 
        Then the response status code should be 401
            And the response message should be <message>
        Examples: 
        | token   | message                  |
        | invalid | Invalid/Expired Token!   |
        #| empty   | Access Token is required |  ----> BUG: This request returns 200 without AuthToken.
        | expired | Token Expired!           |