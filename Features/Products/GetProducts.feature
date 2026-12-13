Feature: Verify Get product scenarios
    
    Background: 
        Given the user is authenticated
        
        
    Scenario: Successfully get the product with valid details
        When the get product request is called with ""
        Then the response status code should be 200
            And the product price should be 1000    