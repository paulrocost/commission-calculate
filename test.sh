#!/bin/bash

# Commission Calculator Test Runner Script

set -e

echo "🧪 Commission Calculator Test Suite"
echo "=================================="

# Function to print colored output
print_status() {
    echo -e "\033[1;34m$1\033[0m"
}

print_success() {
    echo -e "\033[1;32m✅ $1\033[0m"
}

print_error() {
    echo -e "\033[1;31m❌ $1\033[0m"
}

# Check if Docker is available
if ! command -v docker &> /dev/null; then
    print_error "Docker is not installed or not in PATH"
    exit 1
fi

if ! command -v docker compose &> /dev/null; then
    print_error "Docker Compose is not installed or not in PATH"
    exit 1
fi

# Parse command line arguments
TEST_TYPE=${1:-"all"}

case $TEST_TYPE in
    "ui")
        print_status "Running UI Tests Only..."
        docker compose up ui-tests --build --abort-on-container-exit
        ;;
    "api")
        print_status "Running API Tests Only..."
        docker compose up api-tests --build --abort-on-container-exit
        ;;
    "all")
        print_status "Running All Tests (UI + API)..."
        docker compose up ui-tests api-tests --build --abort-on-container-exit
        ;;
    "ui-coverage")
        print_status "Running UI Tests with Coverage..."
        docker build -f ui/Dockerfile.test -t commission-ui-tests ./ui
        docker run --rm commission-ui-tests npm test -- --coverage --watchAll=false
        ;;
    "ui-watch")
        print_status "Running UI Tests in Watch Mode..."
        docker build -f ui/Dockerfile.test -t commission-ui-tests ./ui
        docker run --rm -v $(pwd)/ui:/app -v /app/node_modules commission-ui-tests npm test
        ;;
    "clean")
        print_status "Cleaning up Docker containers and images..."
        docker compose down --rmi all --volumes --remove-orphans 2>/dev/null || true
        print_success "Cleanup complete"
        ;;
    "help")
        echo "Usage: ./test.sh [OPTION]"
        echo ""
        echo "Options:"
        echo "  all          Run all tests (UI + API) [default]"
        echo "  ui           Run UI tests only"
        echo "  api          Run API tests only"
        echo "  ui-coverage  Run UI tests with coverage report"
        echo "  ui-watch     Run UI tests in watch mode"
        echo "  clean        Clean up Docker containers and images"
        echo "  help         Show this help message"
        echo ""
        echo "Examples:"
        echo "  ./test.sh              # Run all tests"
        echo "  ./test.sh ui           # Run only UI tests"
        echo "  ./test.sh ui-coverage  # Run UI tests with coverage"
        ;;
    *)
        print_error "Unknown option: $TEST_TYPE"
        echo "Use './test.sh help' for usage information"
        exit 1
        ;;
esac

if [ $? -eq 0 ] && [ "$TEST_TYPE" != "help" ] && [ "$TEST_TYPE" != "clean" ]; then
    print_success "All tests completed successfully!"
else
    if [ "$TEST_TYPE" != "help" ] && [ "$TEST_TYPE" != "clean" ]; then
        print_error "Tests failed!"
        exit 1
    fi
fi