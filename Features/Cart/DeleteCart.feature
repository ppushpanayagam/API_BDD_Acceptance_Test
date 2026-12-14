@regression
Feature: Verify Delete Cart scenarios

    Background: 
        Given the user is authenticated
        
    Scenario: Successfully delete a cart with valid Id
        When the delete cart request is called with valid 1
        Then the response status code should be 200
            And the deleted cart id 1 should be in the response
        
    Scenario: Failed to delete a cart with invalid Id
        When the delete cart request is called with valid 6365463
        Then the response status code should be 404        