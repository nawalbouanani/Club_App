<?php

namespace App\Application\UseCases;

use App\Domain\User\User;
use App\Domain\User\UserRepositoryInterface;
use Illuminate\Support\Facades\Hash;

class RegisterUser
{
    public function __construct(
        private readonly UserRepositoryInterface $userRepository,
    ) {}

    public function execute(string $name, string $email, string $password): User
    {
        $user = new User(
            id:       null,
            name:     $name,
            email:    $email,
            password: Hash::make($password),
        );

        return $this->userRepository->save($user);
    }
}