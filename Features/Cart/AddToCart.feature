@regression
Feature: Verify Add Products to cart scenarios

    Scenario: Successfully add the products to cart with valid details
        Given the add to cart request set with valid details
        When the Add to cart request is called
        Then the response status code should be 201
            And verify the total discounted percentage