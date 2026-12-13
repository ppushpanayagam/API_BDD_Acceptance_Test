@regression
Feature: Verify Update product details scenarios

    Background: 
        Given the user is authenticated
        
    Scenario: Successfully update the product title with valid product Id
        Given the update product request set with valid details
        When the update product request is called with id 121
        Then the response status code should be 200
            And the response should have updated title of the product
        
    Scenario: Failed to update the product title with invalid product Id
            Given the update product request set with valid details
            When the update product request is called with id 12989891
            Then the response status code should be 404    