Feature: Verify Current user

    Background: 
        Given the user is authenticated
    
    Scenario: Successfully verify Current logged in user
        Given  the get current user request set with valid auth token
        When the get current user request is called
        Then the response status code should be 200
        
    Scenario Outline: Failed to get Current logged in user with invalid auth token
        Given  the get current user request set with invalid <token>
        When the get current user request is called 
        Then the response status code should be 401
        Examples: 
        | token   |
        | invalid |
        | empty   | 