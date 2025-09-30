using AutoMapper;
using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;

namespace LibraryManagementSystem.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepo;
        private readonly IMapper _mapper;

        public BookService(IBookRepository bookRepo, IMapper mapper)
        {
            _bookRepo = bookRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
        {
            try
            {
                var books = await _bookRepo.GetAllAsync();
                return _mapper.Map<IEnumerable<BookDto>>(books);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving books from database.", ex);
            }
        }

        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            try
            {
                var book = await _bookRepo.GetByIdAsync(id);
                return _mapper.Map<BookDto>(book);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while retrieving book with ID {id}.", ex);
            }
        }

        public async Task<BookDto> AddBookAsync(Book bookDto)
        {
            try
            {
                var book = _mapper.Map<Book>(bookDto);
                await _bookRepo.AddAsync(book);
                await _bookRepo.SaveChangesAsync();
                return _mapper.Map<BookDto>(book);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while adding new book.", ex);
            }
        }

        public async Task<bool> UpdateBookAsync(BookDto bookDto)
        {
            try
            {
                var existing = await _bookRepo.GetByIdAsync(bookDto.Id);
                if (existing == null) return false;

                _mapper.Map(bookDto, existing);
                _bookRepo.Update(existing);
                return await _bookRepo.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error  while updating book with ID {bookDto.Id}.", ex);
            }
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            try
            {
                var book = await _bookRepo.GetByIdAsync(id);
                if (book == null) return false;

                _bookRepo.Delete(book);
                return await _bookRepo.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while deleting book with ID {id}.", ex);
            }
        }
    }
}
