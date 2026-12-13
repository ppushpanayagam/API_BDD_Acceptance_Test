@regression
Feature: Verify Get product scenarios
    
    Background: 
        Given the user is authenticated
        
    Scenario: Successfully get the product with product name
        When the get product request is called with valid parameter "iPhone 13 Pro"
        Then the response status code should be 200
            And the product "iPhone 13 Pro" price should be 1099.99
            
    Scenario: Successfully get the product with position of the product
        When the get product request is called with valid position 15 of the product
        Then the response status code should be 200
            And the 15th product Id should be 15
                        