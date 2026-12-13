Feature: Verify Update product details scenarios

    Background: 
        Given the user is authenticated
        
    Scenario: Successfully update the product title with valid details
        Given the update product reqeust set with valid details
        When the update product request is called with id 121
        Then the response status code should be 200
        
    Scenario: Failed to update the product title with invalid details
            Given the update product reqeust set with valid details
            When the update product request is called with id 12989891
            Then the response status code should be 404    